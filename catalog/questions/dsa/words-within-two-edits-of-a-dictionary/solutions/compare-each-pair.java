class Solution {
    public List<String> twoEditWords(String[] queries, String[] dictionary) {
        List<String> result = new ArrayList<>();
        for (String word : queries) {
            for (String candidate : dictionary) {
                int mismatches = 0;
                for (int i = 0; i < word.length() && mismatches <= 2; i++) {
                    if (word.charAt(i) != candidate.charAt(i)) mismatches++;
                }
                if (mismatches <= 2) {
                    result.add(word);
                    break;
                }
            }
        }
        return result;
    }
}
