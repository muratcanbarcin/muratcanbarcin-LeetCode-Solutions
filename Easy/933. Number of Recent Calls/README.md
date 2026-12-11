# 933. Number of Recent Calls

**Difficulty:** Easy
| **Platform:** LeetCode | **Status:** Solved |
| :--- | :--- | 

[Link to Problem on LeetCode](https://leetcode.com/problems/number-of-recent-calls/)

## Problem Description

You have a `RecentCounter` class which counts the number of recent requests within a certain time frame.

Implement the `RecentCounter` class:
- `RecentCounter()` Initializes the counter with zero recent requests.
- `int ping(int t)` Adds a new request at time `t`, where `t` represents some time in milliseconds, and returns the number of requests that have happened in the past `3000` milliseconds (including the new request). Specifically, return the number of requests that have happened in the inclusive range `[t - 3000, t]`.

It is **guaranteed** that every call to `ping` uses a strictly larger value of `t` than the previous call.

### Example 1:

**Input:**  
`["RecentCounter", "ping", "ping", "ping", "ping"]`  
`[[], [1], [100], [3001], [3002]]`  
**Output:**  
`[null, 1, 2, 3, 3]`  
**Explanation:**  
`RecentCounter recentCounter = new RecentCounter();`  
`recentCounter.ping(1);     // requests = [1], range is [-2999, 1], return 1`  
`recentCounter.ping(100);   // requests = [1, 100], range is [-2900, 100], return 2`  
`recentCounter.ping(3001);  // requests = [1, 100, 3001], range is [1, 3001], return 3`  
`recentCounter.ping(3002);  // requests = [1, 100, 3001, 3002], range is [2, 3002], return 3`

## Solution Analysis

The solution uses a **Queue** (FIFO) to maintain a sliding time window of recent request timestamps. On each `ping(t)` call:
- Enqueue the new timestamp `t` into the queue.
- While the queue is not empty and the oldest timestamp at the front is strictly less than `t - 3000`, remove it from the queue.
- Return the current size of the queue, which represents the exact number of requests within `[t - 3000, t]`.

Because timestamps are guaranteed to be strictly increasing, outdated requests always appear at the front of the queue and can be removed in order.

* [Solution.java](./Solution.java)
* [Solution.cs](./Solution.cs)
* [Solution.py](./Solution.py)

### Key Concepts
* **Queue (FIFO) Data Structure:** Naturally models the chronological order of incoming requests, allowing O(1) insertions at the back and O(1) removals from the front.
* **Sliding Time Window:** Maintains only timestamps inside the valid `[t - 3000, t]` window.
* **Time Complexity:** O(1) amortized per `ping` call, as each timestamp is enqueued once and dequeued at most once.
* **Space Complexity:** O(1), since at most 3001 timestamps can exist in the `[t - 3000, t]` window at any given time.

### Performance
- **Time:** O(1) amortized per `ping`
- **Space:** O(1) (at most 3001 elements in the queue)
- **Runtime:** Efficient streaming solution with constant amortized overhead per request.
