class Solution {
    public List<String> ambiguousCoordinates(String s) {
        String digits = s.substring(1, s.length() - 1);
        List<String> answers = new ArrayList<>();
        for (int cut = 1; cut < digits.length(); cut++) {
            for (String x : readings(digits.substring(0, cut))) {
                for (String y : readings(digits.substring(cut))) {
                    answers.add("(" + x + ", " + y + ")");
                }
            }
        }
        return answers;
    }

    private List<String> readings(String part) {
        List<String> found = new ArrayList<>();
        if (part.equals("0") || part.charAt(0) != '0') {
            found.add(part);
        }
        for (int cut = 1; cut < part.length(); cut++) {
            String whole = part.substring(0, cut);
            String frac = part.substring(cut);
            if ((whole.equals("0") || whole.charAt(0) != '0') && frac.charAt(frac.length() - 1) != '0') {
                found.add(whole + "." + frac);
            }
        }
        return found;
    }
}
