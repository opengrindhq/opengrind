class Solution {
    public int numberOfSpecialChars(String word) {
        List<Integer> smalls = new ArrayList<>();
        List<Integer> capitals = new ArrayList<>();
        for (int i = 0; i < word.length(); i++) {
            if (Character.isLowerCase(word.charAt(i))) {
                smalls.add(i);
            } else {
                capitals.add(i);
            }
        }
        Set<Character> paired = new HashSet<>();
        Set<Character> broken = new HashSet<>();
        for (int small : smalls) {
            char letter = word.charAt(small);
            for (int capital : capitals) {
                int gap = 0; // stays 0 when the two are different letters
                if (Character.toLowerCase(word.charAt(capital)) == letter) {
                    gap = capital - small;
                    paired.add(letter);
                }
                if (gap < 0) broken.add(letter);
            }
        }
        return paired.size() - broken.size();
    }
}
