class Solution {
    private final List<String> found = new ArrayList<>();  // every valid string, in alphabetical order

    private void extend(String text, int n) {
        if (text.length() == n) {
            found.add(text);
            return;
        }
        for (char letter : "abc".toCharArray()) {
            if (text.isEmpty() || text.charAt(text.length() - 1) != letter) {  // never the same letter twice in a row
                extend(text + letter, n);
            }
        }
    }

    public String getHappyString(int n, int k) {
        extend("", n);
        return k <= found.size() ? found.get(k - 1) : "";
    }
}
