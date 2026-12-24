class Solution {
    public List<String> wordSubsets(String[] words1, String[] words2) {
        // need[c]: the most copies of letter c that any single word in words2 asks for.
        int[] need = new int[26];
        for (String b : words2) {
            int[] counts = new int[26];
            for (int i = 0; i < b.length(); i++) counts[b.charAt(i) - 'a']++;
            for (int c = 0; c < 26; c++) need[c] = Math.max(need[c], counts[c]);
        }
        List<String> out = new ArrayList<>();
        for (String a : words1) {
            int[] have = new int[26];
            for (int i = 0; i < a.length(); i++) have[a.charAt(i) - 'a']++;
            boolean ok = true;
            for (int c = 0; c < 26; c++) {
                if (have[c] < need[c]) {
                    ok = false; // too few copies of letter c
                    break;
                }
            }
            if (ok) out.add(a);
        }
        return out;
    }
}
