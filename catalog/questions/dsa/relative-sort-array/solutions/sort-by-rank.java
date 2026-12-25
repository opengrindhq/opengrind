import java.util.*;

class Solution {
    public int[] relativeSortArray(int[] arr1, int[] arr2) {
        int last = arr2.length;
        Map<Integer, Integer> rank = new HashMap<>();
        for (int i = 0; i < last; i++) rank.put(arr2[i], i);
        int[][] ranked = new int[arr1.length][];
        for (int i = 0; i < arr1.length; i++) {
            int v = arr1[i];
            // A value that arr2 never names ranks after every value it does.
            int r = rank.getOrDefault(v, last);
            ranked[i] = new int[] {r, v};
        }
        // Compare by rank first, then by value, so the leftover values come out in ascending order.
        Arrays.sort(ranked, (a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int[] result = new int[arr1.length];
        for (int i = 0; i < result.length; i++) result[i] = ranked[i][1];
        return result;
    }
}
