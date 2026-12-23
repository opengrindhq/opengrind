class Solution {
    public List<List<String>> suggestedProducts(String[] products, String searchWord) {
        List<List<String>> answer = new ArrayList<>();
        for (int end = 1; end <= searchWord.length(); end++) {
            String prefix = searchWord.substring(0, end);
            List<String> matches = new ArrayList<>();
            for (String name : products) {
                if (name.startsWith(prefix)) matches.add(name);
            }
            Collections.sort(matches);
            List<String> found = new ArrayList<>();
            for (int i = 0; i < matches.size() && i < 3; i++) {
                found.add(matches.get(i));
            }
            answer.add(found);
        }
        return answer;
    }
}
