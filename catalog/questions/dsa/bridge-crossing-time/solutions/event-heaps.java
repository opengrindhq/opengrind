class Solution {
    public int findCrossingTime(int n, int k, int[][] time) {
        int[][] workers = new int[k][];
        for (int i = 0; i < k; i++) workers[i] = time[i].clone();
        // Sorting by left + right keeps ties in index order, so the largest index is the least efficient worker.
        Arrays.sort(workers, (a, b) -> (a[0] + a[2]) - (b[0] + b[2]));
        PriorityQueue<Integer> waitingLeft = new PriorityQueue<>(Collections.reverseOrder());
        for (int w = 0; w < k; w++) waitingLeft.add(w);
        PriorityQueue<Integer> waitingRight = new PriorityQueue<>(Collections.reverseOrder());
        PriorityQueue<long[]> picking = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        PriorityQueue<long[]> putting = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        long t = 0;
        int toPick = n, arrived = 0;
        while (true) {
            while (!putting.isEmpty() && putting.peek()[0] <= t) waitingLeft.add((int) putting.poll()[1]);
            while (!picking.isEmpty() && picking.peek()[0] <= t) waitingRight.add((int) picking.poll()[1]);
            if (!waitingRight.isEmpty()) {
                int w = waitingRight.poll();
                t += workers[w][2];
                arrived++;
                long ready = t + workers[w][3];
                if (arrived == n) return (int) t;
                putting.add(new long[]{ready, w});
            } else if (!waitingLeft.isEmpty() && toPick > 0) {
                int w = waitingLeft.poll();
                t += workers[w][0];
                toPick--;
                long ready = t + workers[w][1];
                picking.add(new long[]{ready, w});
            } else {
                // The bridge stays free until the next worker finishes a step.
                long nextFinish = -1;
                if (!picking.isEmpty()) nextFinish = picking.peek()[0];
                if (!putting.isEmpty() && (nextFinish < 0 || putting.peek()[0] < nextFinish)) nextFinish = putting.peek()[0];
                t = nextFinish;
            }
        }
    }
}
