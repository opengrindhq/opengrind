class Solution {
    public boolean hasCommonSupersequence(int[] arr1, int[] arr2) {
        Map<Integer, Integer> pos = new HashMap<>();
        for (int i = 0; i < arr2.length; i++) pos.put(arr2[i], i);
        int last = -1;
        for (int v : arr1) {
            int p = pos.getOrDefault(v, -1);
            if (p < 0) continue; // not in arr2, so it can't clash
            // Every shared number so far sits at last or before it.
            if (p < last) return false;
            last = p;
        }
        return true;
    }
}
