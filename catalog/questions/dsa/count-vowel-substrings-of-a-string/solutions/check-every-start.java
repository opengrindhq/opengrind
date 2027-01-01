class Solution {
    public int countVowelSubstrings(String word) {
        String vowels = "aeiou";
        int total = 0;
        int n = word.length();
        for (int start = 0; start < n; start++) {
            Set<Character> seen = new HashSet<>();
            int found = 0;
            int end = start;
            while (end < n && vowels.indexOf(word.charAt(end)) >= 0) {
                seen.add(word.charAt(end));
                if (seen.size() == 5) {
                    found++;
                }
                end++;
            }
            total += found;
        }
        return total;
    }
}
