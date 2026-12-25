class Solution {
    public int maxNumberOfBalloons(String text) {
        String word = "balloon";
        StringBuilder letters = new StringBuilder(text);
        int made = 0;
        while (true) {
            StringBuilder spare = new StringBuilder(letters); // the letters no copy has used yet
            for (int i = 0; i < word.length(); i++) {
                String letter = word.substring(i, i + 1);
                int place = spare.indexOf(letter);
                if (place == -1) {
                    return made;
                }
                spare.deleteCharAt(place); // used: nothing else can take it
            }
            letters = spare;
            made++;
        }
    }
}
