class Solution {
    // rest is kept in rising order, so the halves come out from smallest to largest
    private void build(String front, String rest, List<String> halves) {
        if (rest.isEmpty()) {
            halves.add(front);
            return;
        }
        for (int k = 0; k < rest.length(); k++) {
            if (k > 0 && rest.charAt(k) == rest.charAt(k - 1)) continue;
            build(front + rest.charAt(k), rest.substring(0, k) + rest.substring(k + 1), halves);
        }
    }

    public String nextPalindrome(String s) {
        int n = s.length();
        int m = n / 2;
        String middle = n % 2 == 1 ? s.substring(m, m + 1) : "";
        char[] digits = s.substring(0, m).toCharArray();
        Arrays.sort(digits);
        List<String> halves = new ArrayList<>();
        build("", new String(digits), halves);
        for (String half : halves) {
            String made = half + middle + new StringBuilder(half).reverse();
            if (made.compareTo(s) > 0) return made;
        }
        return "";
    }
}
