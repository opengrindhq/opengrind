class Solution {
    public List<String> commonChars(String[] words) {
        List<StringBuilder> rest = new ArrayList<>();  // the copies still unused in every other word
        for (int w = 1; w < words.length; w++) rest.add(new StringBuilder(words[w]));
        List<String> answer = new ArrayList<>();
        for (int k = 0; k < words[0].length(); k++) {
            String letter = String.valueOf(words[0].charAt(k));
            List<Integer> places = new ArrayList<>();
            for (StringBuilder word : rest) {
                int place = word.indexOf(letter);
                if (place < 0) break;
                places.add(place);
            }
            if (places.size() == rest.size()) {
                for (int w = 0; w < rest.size(); w++) rest.get(w).deleteCharAt(places.get(w));  // each copy pairs up only once
                answer.add(letter);
            }
        }
        return answer;
    }
}
