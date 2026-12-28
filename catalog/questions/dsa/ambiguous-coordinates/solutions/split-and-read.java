class Solution {
    public List<String> ambiguousCoordinates(String s) {
        String digits = s.substring(1, s.length() - 1);
        List<String> answers = new ArrayList<>();
        for (int cut = 1; cut < digits.length(); cut++) {
            String xPart = digits.substring(0, cut);
            String yPart = digits.substring(cut);
            List<String> xs = readings(xPart);
            List<String> ys = readings(yPart);
            for (String x : xs) {
                for (String y : ys) {
                    answers.add("(" + x + ", " + y + ")");
                }
            }
        }
        return answers;
    }

    private List<String> readings(String part) {
        List<String> found = new ArrayList<>();
        String reading = part;
        boolean frontOk = part.equals("0") || part.charAt(0) != '0';
        boolean allowed = frontOk;  // with no point, only the front matters
        if (allowed) {
            found.add(reading);
        }
        for (int point = 1; point < part.length(); point++) {
            String whole = part.substring(0, point);
            String frac = part.substring(point);
            reading = whole + "." + frac;
            frontOk = whole.equals("0") || whole.charAt(0) != '0';
            boolean endOk = frac.charAt(frac.length() - 1) != '0';
            allowed = frontOk && endOk;
            if (allowed) {
                found.add(reading);
            }
        }
        return found;
    }
}
