class Solution {
    public int kSimilarity(String s1, String s2) {
        int n = s1.length();
        List<String> frontier = List.of(s1);
        Set<String> seen = new HashSet<>();
        seen.add(s1);
        int steps = 0;
        while (!frontier.contains(s2)) {
            List<String> reached = new ArrayList<>();
            for (String cur : frontier) {
                char[] letters = cur.toCharArray();
                // The leftmost wrong position must receive s2[i] from some later wrong position.
                int i = 0;
                while (letters[i] == s2.charAt(i)) i++;
                char need = s2.charAt(i);
                for (int j = i + 1; j < n; j++) {
                    if (letters[j] == need && letters[j] != s2.charAt(j)) {
                        letters[j] = letters[i];
                        letters[i] = need;
                        String nxt = new String(letters);
                        letters[i] = letters[j];
                        letters[j] = need;
                        if (seen.add(nxt)) reached.add(nxt);
                    }
                }
            }
            frontier = reached;
            steps++;
        }
        return steps;
    }
}
