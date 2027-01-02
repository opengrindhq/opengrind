class Solution {
    public List<String> reportWords(String text, int start, int end) {
        List<String> words = new ArrayList<>();
        StringBuilder letters = new StringBuilder();
        for (int i = start; i <= end; i++) {
            char c = i < end ? text.charAt(i) : ' ';
            if (c != ' ') {
                letters.append(c);
            } else if (letters.length() > 0) {
                words.add(letters.toString());
                letters.setLength(0);
            }
        }
        List<String> repeated = new ArrayList<>();
        for (int i = 0; i < words.size(); i++) {
            String word = words.get(i);
            int count = 0;
            for (String other : words)
                if (other.equals(word)) count++;
            if (count > 1 && !repeated.contains(word)) repeated.add(word);
        }
        Collections.sort(repeated);
        List<String> out = new ArrayList<>();
        out.add(String.valueOf(words.size()));
        out.addAll(repeated);
        return out;
    }
}
