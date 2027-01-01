class Solution {
    public boolean hasCommonSupersequence(int[] arr1, int[] arr2) {
        Map<Integer, Integer> pos = new HashMap<>();
        for (int i = 0; i < arr2.length; i++) pos.put(arr2[i], i);
        for (int i = 0; i < arr1.length; i++) {
            int a = arr1[i];
            int pa = pos.getOrDefault(a, -1);
            if (pa < 0) continue; // arr2 says nothing about a number it doesn't hold
            for (int j = i + 1; j < arr1.length; j++) {
                int b = arr1[j];
                int pb = pos.getOrDefault(b, -1);
                // a comes before b in arr1, so it must in arr2 too.
                if (pb >= 0 && pb < pa) return false;
            }
        }
        return true;
    }
}
