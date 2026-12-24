import java.util.ArrayList;
import java.util.Arrays;
import java.util.Comparator;
import java.util.List;

class Solution {
    private record Ranked(int r, char ch) {}

    public String customSortString(String order, String s) {
        int last = order.length();
        int[] rank = new int[26];
        Arrays.fill(rank, last);
        for (int i = 0; i < last; i++) rank[order.charAt(i) - 'a'] = i;
        List<Ranked> ranked = new ArrayList<>();
        for (char ch : s.toCharArray()) {
            // A letter that order never mentions ranks after every letter it does.
            int r = rank[ch - 'a'];
            ranked.add(new Ranked(r, ch));
        }
        List<Ranked> byRank = new ArrayList<>(ranked);
        byRank.sort(Comparator.comparingInt(Ranked::r));
        StringBuilder out = new StringBuilder();
        for (Ranked pair : byRank) out.append(pair.ch());
        return out.toString();
    }
}
