import java.util.regex.Matcher;
import java.util.regex.Pattern;

class Solution {
    public String decodeString(String s) {
        Pattern group = Pattern.compile("([0-9]+)\\[([a-z]*)\\]");  // a count, then brackets with only letters inside
        while (s.contains("[")) {
            StringBuilder expanded = new StringBuilder();
            int done = 0;
            Matcher found = group.matcher(s);
            while (found.find()) {
                int start = found.start(), end = found.end();
                int times = Integer.parseInt(found.group(1));
                String text = found.group(2);
                String copies = text.repeat(times);
                expanded.append(s, done, start).append(copies);
                done = end;
            }
            s = expanded + s.substring(done);
        }
        return s;
    }
}
