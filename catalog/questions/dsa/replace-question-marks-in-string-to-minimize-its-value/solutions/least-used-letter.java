class Solution {
    public String minimizeStringValue(String s) {
        int[] counts = new int[26];
        for (char ch : s.toCharArray()) {
            if (ch != '?') counts[ch - 'a']++;
        }
        List<Integer> chosen = new ArrayList<>();
        for (char ch : s.toCharArray()) {
            if (ch != '?') continue;
            // Strict comparison keeps the smallest letter on a tie.
            int best = 0;
            for (int i = 1; i < 26; i++) {
                if (counts[i] < counts[best]) best = i;
            }
            chosen.add(best);
            counts[best]++;
        }
        Collections.sort(chosen);
        StringBuilder out = new StringBuilder();
        int next = 0;
        for (char ch : s.toCharArray()) {
            if (ch == '?') {
                out.append((char) ('a' + chosen.get(next++)));
            } else {
                out.append(ch);
            }
        }
        return out.toString();
    }
}
