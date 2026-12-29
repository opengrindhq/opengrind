class Solution {
    public List<String> reverseStrings(List<String> strings) {
        List<String> result = new ArrayList<>();
        for (String s : strings) {
            StringBuilder built = new StringBuilder();
            for (char ch : s.toCharArray()) built.insert(0, ch);
            result.add(built.toString());
        }
        return result;
    }
}
