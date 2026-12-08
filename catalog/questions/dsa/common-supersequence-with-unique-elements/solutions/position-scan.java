class Solution {
    public boolean hasCommonSupersequence(int[] arr1, int[] arr2) {
        Map<Integer, Integer> pos = new HashMap<>();
        for (int i = 0; i < arr2.length; i++) pos.put(arr2[i], i);
        int last = -1;
        for (int v : arr1) {
            Integer p = pos.get(v);
            if (p == null) continue;
            if (p < last) return false;
            last = p;
        }
        return true;
    }
}
