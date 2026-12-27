class Solution {
    public List<List<Integer>> topInWindows(int[] nums, int size, int top) {
        // {value, position}, the largest value comes out first
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> a[0] != b[0] ? Integer.compare(b[0], a[0]) : Integer.compare(b[1], a[1]));
        List<List<Integer>> result = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            heap.add(new int[]{nums[i], i});
            int start = i - size + 1; // the window is start..i
            if (start < 0) continue;
            List<Integer> picked = new ArrayList<>(); // positions of this window's largest values, largest first
            while (picked.size() < top) {
                while (heap.peek()[1] < start) heap.poll(); // left of the window, so never needed again
                picked.add(heap.poll()[1]);
            }
            List<Integer> largest = new ArrayList<>();
            for (int pos : picked) {
                heap.add(new int[]{nums[pos], pos}); // the next window may need it too
                largest.add(nums[pos]);
            }
            result.add(largest);
        }
        return result;
    }
}
