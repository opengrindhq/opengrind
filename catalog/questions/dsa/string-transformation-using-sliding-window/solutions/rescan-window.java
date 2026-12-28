class Solution {
    public String transformString(String s, int k) {
        StringBuilder rest = new StringBuilder(s);
        StringBuilder out = new StringBuilder();
        while (rest.length() > 0) {
            String window = rest.substring(0, Math.min(k, rest.length()));
            char smallest = window.charAt(0);
            for (char c : window.toCharArray()) {
                if (c < smallest) smallest = c;
            }
            int spot = window.indexOf(smallest);
            rest.deleteCharAt(spot);
            out.append(smallest);
        }
        return out.toString();
    }
}
