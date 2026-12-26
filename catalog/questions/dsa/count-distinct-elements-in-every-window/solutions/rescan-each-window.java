class Solution {
    public int[] distinctCounts(int[] arr, int k) {
        int[] result = new int[arr.length - k + 1];
        for (int start = 0; start < arr.length - k + 1; start++) {
            List<Integer> seen = new ArrayList<>(); // one copy of each value in this window
            for (int i = start; i < start + k; i++) {
                int value = arr[i];
                if (!seen.contains(value)) seen.add(value);
            }
            result[start] = seen.size();
        }
        return result;
    }
}
