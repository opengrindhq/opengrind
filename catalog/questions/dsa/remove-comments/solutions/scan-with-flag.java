class Solution {
    public List<String> removeComments(String[] source) {
        List<String> answer = new ArrayList<>();
        StringBuilder current = new StringBuilder();  // carries on past a source line break inside a block comment
        boolean inBlock = false;
        for (String line : source) {
            int i = 0;
            while (i < line.length()) {
                boolean hasPair = i + 1 < line.length();
                if (inBlock) {
                    if (hasPair && line.charAt(i) == '*' && line.charAt(i + 1) == '/') {
                        inBlock = false;
                        i += 2;
                    } else {
                        i++;
                    }
                } else if (hasPair && line.charAt(i) == '/' && line.charAt(i + 1) == '/') {
                    break;
                } else if (hasPair && line.charAt(i) == '/' && line.charAt(i + 1) == '*') {
                    inBlock = true;
                    i += 2;
                } else {
                    current.append(line.charAt(i));
                    i++;
                }
            }
            if (!inBlock && current.length() > 0) {
                answer.add(current.toString());
                current.setLength(0);
            }
        }
        return answer;
    }
}
