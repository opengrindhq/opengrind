import java.util.*;

class Solution {
    public int getMinSwaps(String num, int k) {
        // Make every arrangement once: put each digit into every gap of the shorter ones.
        Set<String> made = new HashSet<>(List.of(""));
        for (char digit : num.toCharArray()) {
            Set<String> grown = new HashSet<>();
            for (String part : made) {
                for (int p = 0; p <= part.length(); p++) {
                    grown.add(part.substring(0, p) + digit + part.substring(p));
                }
            }
            made = grown;
        }
        List<String> order = new ArrayList<>(made);
        Collections.sort(order);

        // The kth one that is larger than num.
        String target = "";
        int count = 0;
        for (String candidate : order) {
            if (candidate.compareTo(num) > 0) count++;
            if (count == k) {
                target = candidate;
                break;
            }
        }

        // Everything one swap away, then two swaps away, until the target turns up.
        List<List<String>> layers = new ArrayList<>();
        layers.add(List.of(num));
        Set<String> seen = new HashSet<>(List.of(num));
        int swaps = 0;
        while (!layers.get(swaps).contains(target)) {
            List<String> reached = new ArrayList<>();
            for (String arrangement : layers.get(swaps)) {
                for (int p = 0; p + 1 < num.length(); p++) {
                    String swapped = arrangement.substring(0, p) + arrangement.charAt(p + 1)
                            + arrangement.charAt(p) + arrangement.substring(p + 2);
                    if (seen.add(swapped)) reached.add(swapped);
                }
            }
            layers.add(reached);
            swaps++;
        }
        return swaps;
    }
}
