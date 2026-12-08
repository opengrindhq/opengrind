class Solution {
    public int[] findKDistantIndices(int[] nums, int key, int k) {
        int n = nums.length;
        List<Integer> keyPositions = new ArrayList<>();
        for (int j = 0; j < n; j++) {
            if (nums[j] == key) {
                keyPositions.add(j);
            }
        }
        int[] answer = new int[n];
        int count = 0;
        int p = 0;
        for (int i = 0; i < n; i++) {
            while (p < keyPositions.size() && keyPositions.get(p) < i - k) {
                p++;
            }
            if (p < keyPositions.size() && keyPositions.get(p) <= i + k) {
                answer[count++] = i;
            }
        }
        return Arrays.copyOf(answer, count);
    }
}
