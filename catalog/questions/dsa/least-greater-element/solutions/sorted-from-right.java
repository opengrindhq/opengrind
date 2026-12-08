class Solution {
    public int[] leastGreaterElement(int[] arr) {
        TreeSet<Integer> seen = new TreeSet<>();
        int[] result = new int[arr.length];
        for (int i = arr.length - 1; i >= 0; i--) {
            Integer higher = seen.higher(arr[i]);
            result[i] = higher == null ? -1 : higher;
            seen.add(arr[i]);
        }
        return result;
    }
}
