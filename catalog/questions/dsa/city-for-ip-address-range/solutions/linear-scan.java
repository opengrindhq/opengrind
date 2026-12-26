class Solution {
    public String findCity(List<List<String>> ranges, String ip) {
        long target = toNumber(ip);
        for (List<String> range : ranges) {
            long startNumber = toNumber(range.get(0)), endNumber = toNumber(range.get(1));
            if (startNumber <= target && target <= endNumber) {
                return range.get(2);
            }
        }
        return "";
    }

    private long toNumber(String address) {
        String[] parts = address.split("\\.");
        long value = 0;
        for (String part : parts) {
            value = value * 256 + Long.parseLong(part);
        }
        return value;
    }
}
