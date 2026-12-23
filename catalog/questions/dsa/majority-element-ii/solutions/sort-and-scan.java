class Solution {
    public List<Integer> majorityElement(int[] nums) {
        int n = nums.length;
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        List<Integer> result = new ArrayList<>();
        int start = 0;
        while (start < n) {
            int value = ordered[start];
            int end = start;
            while (end < n && ordered[end] == value) end++;
            int count = end - start; // the length of this run
            int tripled = 3 * count;
            if (tripled > n) result.add(value);
            start = end;
        }
        return result;
    }
}
