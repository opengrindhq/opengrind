class Solution {
    public boolean isPossible(int[] target) {
        if (target.length == 1) return target[0] == 1;
        PriorityQueue<Long> heap = new PriorityQueue<>(Collections.reverseOrder());
        long total = 0;
        for (int value : target) {
            heap.add((long) value);
            total += value;
        }
        while (true) {
            long largest = heap.poll();
            long rest = total - largest;
            if (largest == 1 || rest == 1) return true;
            if (largest <= rest || largest % rest == 0) return false;
            long remainder = largest % rest;
            total = rest + remainder;
            heap.add(remainder);
        }
    }
}
