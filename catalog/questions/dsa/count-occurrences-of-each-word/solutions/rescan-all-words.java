class Solution {
    public List<String> countWords(String s) {
        List<String> words = new ArrayList<>();
        StringTokenizer tokens = new StringTokenizer(s);
        while (tokens.hasMoreTokens()) {
            words.add(tokens.nextToken());
        }
        List<String> answer = new ArrayList<>();
        for (int i = 0; i < words.size(); i++) {
            String word = words.get(i);
            int count = 0;
            for (String other : words) {
                if (other.equals(word)) {
                    count++;
                }
            }
            if (words.indexOf(word) == i) {
                answer.add(word + " " + count);
            }
        }
        return answer;
    }
}
