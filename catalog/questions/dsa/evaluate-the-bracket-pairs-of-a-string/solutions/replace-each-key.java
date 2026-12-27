class Solution {
    public String evaluate(String s, List<List<String>> knowledge) {
        for (List<String> entry : knowledge) {
            String pair = "(" + entry.get(0) + ")";
            s = s.replace(pair, entry.get(1));
        }
        s = s.replaceAll("\\([a-z]+\\)", "?");
        return s;
    }
}
