class Solution {
    public List<String> spellchecker(String[] wordlist, String[] queries) {
        List<String> answer = new ArrayList<>();
        for (String query : queries) {
            String pick = "";
            for (int i = 0; i < wordlist.length; i++) {
                if (wordlist[i].equals(query)) {
                    pick = wordlist[i];
                    break;
                }
            }
            if (pick.isEmpty()) {
                for (int j = 0; j < wordlist.length; j++) {
                    if (wordlist[j].toLowerCase().equals(query.toLowerCase())) {
                        pick = wordlist[j];
                        break;
                    }
                }
            }
            if (pick.isEmpty()) {
                for (int k = 0; k < wordlist.length; k++) {
                    if (shapeOf(wordlist[k]).equals(shapeOf(query))) {
                        pick = wordlist[k];
                        break;
                    }
                }
            }
            answer.add(pick);
        }
        return answer;
    }

    private String shapeOf(String word) {
        StringBuilder shape = new StringBuilder();
        for (char c : word.toLowerCase().toCharArray()) {
            shape.append("aeiou".indexOf(c) >= 0 ? '*' : c);
        }
        return shape.toString();
    }
}
