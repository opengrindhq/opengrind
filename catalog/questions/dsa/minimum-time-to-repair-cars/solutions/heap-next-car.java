import java.util.PriorityQueue;

class Solution {
    public long repairCars(int[] ranks, int cars) {
        // Each entry is {minute this mechanic would finish one more car, rank, cars it has so far}.
        PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        for (int rank : ranks) heap.add(new long[]{rank, rank, 0});
        long minutes = 0;
        for (int car = 1; car <= cars; car++) {
            long[] soonest = heap.poll();  // the soonest finisher takes this car
            long finish = soonest[0], rank = soonest[1], done = soonest[2];
            minutes = Math.max(minutes, finish);
            done++;
            long nextFinish = rank * (done + 1) * (done + 1);
            heap.add(new long[]{nextFinish, rank, done});
        }
        return minutes;
    }
}
