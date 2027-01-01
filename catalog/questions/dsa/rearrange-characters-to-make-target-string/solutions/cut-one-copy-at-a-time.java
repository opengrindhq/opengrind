class Solution {
    public int rearrangeCharacters(String s, String target) {
        String letters = s;
        int made = 0;
        while (made < s.length()) { // a copy uses at least one letter, so there are never more copies than that
            StringBuilder spare = new StringBuilder(letters); // the letters no copy has used yet
            for (int i = 0; i < target.length(); i++) {
                String letter = target.substring(i, i + 1);
                int place = spare.indexOf(letter);
                if (place < 0) {
                    return made;
                }
                spare.deleteCharAt(place); // used: nothing else can take it
            }
            letters = spare.toString();
            made++;
        }
        return made;
    }
}
