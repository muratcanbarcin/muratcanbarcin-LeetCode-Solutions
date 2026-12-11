import java.util.LinkedList;
import java.util.Queue;

class Solution {

    private Queue<Integer> requests = new LinkedList<>();

    public RecentCounter() {

    }

    public int ping(int t) {
        requests.add(t);
        while (!requests.isEmpty() && requests.peek() < t - 3000) {
            requests.poll();
        }

        return requests.size();
    }
}
