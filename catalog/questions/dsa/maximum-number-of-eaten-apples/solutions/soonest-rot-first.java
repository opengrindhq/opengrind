class Solution {
    public int eatenApples(int[] apples, int[] days) {
        // Each entry is {rot day, apples left in that batch}; the batch that rots soonest is on top.
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> Integer.compare(a[0], b[0]));
        int n = apples.length;
        int eaten = 0;
        int day = 0;
        while (day < n || !heap.isEmpty()) {
            if (day < n && apples[day] > 0) heap.offer(new int[] {day + days[day], apples[day]});
            while (!heap.isEmpty() && heap.peek()[0] <= day) heap.poll();
            if (!heap.isEmpty()) {
                int[] batch = heap.peek();
                int left = batch[1] - 1;
                batch[1] = left;
                eaten++;
                if (left == 0) heap.poll();
            }
            day++;
        }
        return eaten;
    }
}
