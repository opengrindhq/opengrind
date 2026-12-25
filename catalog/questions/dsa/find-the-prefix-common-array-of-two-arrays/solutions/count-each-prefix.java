import java.util.*;

class Solution {
    public int[] findThePrefixCommonArray(int[] a, int[] b) {
        int[] result = new int[a.length];
        for (int i = 0; i < a.length; i++) {
            Set<Integer> firstA = new HashSet<>();
            Set<Integer> firstB = new HashSet<>();
            for (int j = 0; j <= i; j++) {
                firstA.add(a[j]);
                firstB.add(b[j]);
            }
            Set<Integer> shared = new HashSet<>(firstA);
            shared.retainAll(firstB);
            result[i] = shared.size();
        }
        return result;
    }
}
