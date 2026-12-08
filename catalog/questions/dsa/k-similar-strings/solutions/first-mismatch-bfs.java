class Solution {
    public int kSimilarity(String s1, String s2) {
        int n = s1.length();
        Set<String> seen = new HashSet<>();
        seen.add(s1);
        Set<String> frontier = new HashSet<>();
        frontier.add(s1);
        int steps = 0;
        while (!frontier.contains(s2)) {
            Set<String> next = new HashSet<>();
            for (String cur : frontier) {
                char[] letters = cur.toCharArray();
                int i = 0;
                while (letters[i] == s2.charAt(i)) i++;
                for (int j = i + 1; j < n; j++) {
                    if (letters[j] == s2.charAt(i) && letters[j] != s2.charAt(j)) {
                        char t = letters[i];
                        letters[i] = letters[j];
                        letters[j] = t;
                        String cand = new String(letters);
                        t = letters[i];
                        letters[i] = letters[j];
                        letters[j] = t;
                        if (seen.add(cand)) next.add(cand);
                    }
                }
            }
            frontier = next;
            steps++;
        }
        return steps;
    }
}
