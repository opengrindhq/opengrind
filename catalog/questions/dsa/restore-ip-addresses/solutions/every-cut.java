class Solution {
    public List<String> restoreIpAddresses(String s) {
        List<String> answers = new ArrayList<>();
        for (int first = 1; first < s.length(); first++) {
            for (int second = first + 1; second < s.length(); second++) {
                for (int third = second + 1; third < s.length(); third++) {
                    List<String> parts = List.of(
                        s.substring(0, first), s.substring(first, second), s.substring(second, third), s.substring(third));
                    List<String> broken = new ArrayList<>(); // the parts that break a rule
                    for (String part : parts) {
                        if (!valid(part)) broken.add(part);
                    }
                    if (broken.isEmpty()) answers.add(String.join(".", parts));
                }
            }
        }
        return answers;
    }

    private boolean valid(String part) {
        return part.length() >= 1 && part.length() <= 3
            && (part.equals("0") || (part.charAt(0) != '0' && Integer.parseInt(part) <= 255));
    }
}
