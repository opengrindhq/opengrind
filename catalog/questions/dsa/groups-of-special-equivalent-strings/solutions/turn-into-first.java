class Solution {
    public int numSpecialEquivGroups(String[] words) {
        List<String> firsts = new ArrayList<>();
        for (String word : words) {
            boolean joined = false;
            for (String first : firsts) {
                if (canBecome(word, first)) {
                    joined = true;
                    break;
                }
            }
            if (!joined) {
                firsts.add(word);
            }
        }
        return firsts.size();
    }

    private boolean canBecome(String word, String goal) {
        char[] letters = word.toCharArray();
        for (int i = 0; i < letters.length; i++) {
            int j = i;
            while (j < letters.length && letters[j] != goal.charAt(i)) {
                j += 2;
            }
            if (j >= letters.length) {
                return false;
            }
            char moved = letters[i];
            letters[i] = letters[j];
            letters[j] = moved;
        }
        return true;
    }
}
