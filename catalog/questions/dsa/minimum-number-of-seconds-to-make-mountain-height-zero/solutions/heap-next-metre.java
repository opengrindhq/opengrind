import java.util.PriorityQueue;

class Solution {
    public long minNumberOfSeconds(int mountainHeight, int[] workerTimes) {
        // Each entry is {second this worker would finish one more metre, worker, metres it has so far}.
        PriorityQueue<long[]> heap = new PriorityQueue<>(
            (a, b) -> a[0] != b[0] ? Long.compare(a[0], b[0]) : Long.compare(a[1], b[1]));
        for (int worker = 0; worker < workerTimes.length; worker++) {
            heap.add(new long[]{workerTimes[worker], worker, 0});
        }
        long seconds = 0;
        for (int metre = 1; metre <= mountainHeight; metre++) {
            long[] soonest = heap.poll();  // the soonest finisher takes this metre
            long finish = soonest[0], worker = soonest[1], done = soonest[2];
            seconds = finish;  // offers only grow, so the latest one taken is the largest
            done++;
            long extra = workerTimes[(int) worker] * (done + 1);  // each metre is slower than the one before
            long nextFinish = finish + extra;
            heap.add(new long[]{nextFinish, worker, done});
        }
        return seconds;
    }
}
