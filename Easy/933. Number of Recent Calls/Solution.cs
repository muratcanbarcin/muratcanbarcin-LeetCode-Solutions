using System.Collections.Generic;

public class RecentCounter {

    private Queue<int> requests = new Queue<int>();

    public RecentCounter() {

    }

    public int Ping(int t) {
        requests.Enqueue(t);
        while (requests.Count > 0 && requests.Peek() < t - 3000) {
            requests.Dequeue();
        }

        return requests.Count;
    }
}
