class Solution {
    public String moveHashesToFront(String text) {
        StringBuilder front = new StringBuilder();
        StringBuilder rest = new StringBuilder();
        for (char c : text.toCharArray()) {
            if (c == '#') front.append(c);
            else rest.append(c);
        }
        return front.append(rest).toString();
    }
}
