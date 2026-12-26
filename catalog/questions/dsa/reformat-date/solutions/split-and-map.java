class Solution {
    public String reformatDate(String date) {
        String[] months = {"Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"};
        String[] parts = date.split(" ");
        String dayPart = parts[0], monthPart = parts[1], yearPart = parts[2];
        String digits = dayPart.substring(0, dayPart.length() - 2); // the suffix is always two letters
        int day = Integer.parseInt(digits);
        int place = Arrays.asList(months).indexOf(monthPart); // places start at 0
        int month = place + 1;
        String monthText = toText(month);
        String dayText = toText(day);
        String answer = yearPart + "-" + monthText + "-" + dayText;
        return answer;
    }

    private String toText(int number) {
        String text = String.format("%02d", number); // a 0 in front when there is one digit
        return text;
    }
}
