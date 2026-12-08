class Solution {
    public int minExtractOperations(int[] current, int[] desired) {
        if (current.length != desired.length) return -1;
        int[] a = current.clone(), b = desired.clone();
        Arrays.sort(a);
        Arrays.sort(b);
        if (!Arrays.equals(a, b)) return -1;
        int kept = 0;
        for (int value : desired) {
            if (kept < current.length && value == current[kept]) kept++;
        }
        return current.length - kept;
    }
}
