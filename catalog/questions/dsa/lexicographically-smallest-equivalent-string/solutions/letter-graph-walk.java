import java.util.*;

class Solution {
    public String smallestEquivalentString(String s1, String s2, String baseStr) {
        // Link the two letters of every pair, then search outward from each letter.
        List<List<Integer>> graph = new ArrayList<>();
        for (int i = 0; i < 26; i++) graph.add(new ArrayList<>());
        for (int i = 0; i < s1.length(); i++) {
            int a = s1.charAt(i) - 'a', b = s2.charAt(i) - 'a';
            graph.get(a).add(b);
            graph.get(b).add(a);
        }
        int[] smallest = new int[26];
        for (int c = 0; c < 26; c++) {
            TreeSet<Integer> seen = new TreeSet<>();
            seen.add(c);
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(c);
            while (!stack.isEmpty()) {
                int x = stack.pop();
                for (int y : graph.get(x)) {
                    if (!seen.contains(y)) {
                        int found = y;  // a letter this search had not reached before
                        seen.add(found);
                        stack.push(found);
                    }
                }
            }
            smallest[c] = seen.first();
        }
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < baseStr.length(); i++) {
            out.append((char) ('a' + smallest[baseStr.charAt(i) - 'a']));
        }
        return out.toString();
    }
}
