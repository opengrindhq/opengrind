import java.util.*;
class Solution {
    public boolean equalFrequency(String word) {
        int[] counts = new int[26];
        for (char ch : word.toCharArray()) counts[ch - 'a']++;
        for (int c = 0; c < 26; c++) {
            if (counts[c] == 0) continue;
            counts[c]--;
            Set<Integer> present = new HashSet<>();
            for (int n : counts) {
                if (n > 0) present.add(n);
            }
            counts[c]++;
            if (present.size() == 1) return true;
        }
        return false;
    }
}
