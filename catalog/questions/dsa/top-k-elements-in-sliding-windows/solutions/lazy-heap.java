class Solution {
    public List<List<Integer>> topInWindows(int[] nums, int size, int top) {
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> a[0] != b[0] ? Integer.compare(b[0], a[0]) : Integer.compare(b[1], a[1]));
        List<List<Integer>> result = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            heap.add(new int[]{nums[i], i});
            int start = i - size + 1;
            if (start < 0) continue;
            List<int[]> picked = new ArrayList<>();
            while (picked.size() < top) {
                int[] item = heap.poll();
                if (item[1] < start) continue;
                picked.add(item);
            }
            List<Integer> window = new ArrayList<>();
            for (int[] item : picked) {
                window.add(item[0]);
                heap.add(item);
            }
            result.add(window);
        }
        return result;
    }
}
