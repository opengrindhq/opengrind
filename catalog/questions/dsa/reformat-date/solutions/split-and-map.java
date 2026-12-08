class Solution {
    public String reformatDate(String date) {
        String[] months = {"Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"};
        String[] parts = date.split(" ");
        int day = Integer.parseInt(parts[0].substring(0, parts[0].length() - 2));
        int month = Arrays.asList(months).indexOf(parts[1]) + 1;
        int year = Integer.parseInt(parts[2]);
        return String.format("%04d-%02d-%02d", year, month, day);
    }
}
