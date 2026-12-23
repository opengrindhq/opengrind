class Solution {
    public int[] advantageCount(int[] nums1, int[] nums2) {
        int n = nums2.length;
        List<Integer> remaining = new ArrayList<>();
        for (int value : nums1) remaining.add(value);
        Collections.sort(remaining);
        // Positions from the weakest opponent up.
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (x, y) -> Integer.compare(nums2[x], nums2[y]));
        int[] answer = new int[n];
        for (int i : order) {
            // When no number left can win, the smallest is spent.
            int beat = 0;
            for (int j = 0; j < remaining.size(); j++) {
                if (remaining.get(j) > nums2[i]) {
                    beat = j;
                    break;
                }
            }
            answer[i] = remaining.remove(beat);
        }
        return answer;
    }
}
