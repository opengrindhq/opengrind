import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public int maxDifference(String s) {
        int[] counts = new int[26];
        for (char letter : s.toCharArray()) counts[letter - 'a']++;
        List<Integer> odds = new ArrayList<>();
        List<Integer> evens = new ArrayList<>();
        for (int count : counts) {
            if (count == 0) continue;  // this letter isn't in s
            if (count % 2 == 1) odds.add(count);
            else evens.add(count);
        }
        List<Integer> differences = new ArrayList<>();
        for (int odd : odds) {
            for (int even : evens) {
                int difference = odd - even;
                differences.add(difference);
            }
        }
        return Collections.max(differences);
    }
}
