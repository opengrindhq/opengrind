class Codec {
    private final Map<String, String> longByShort = new HashMap<>();

    public String encode(String longUrl) {
        // A new number for every call, so no two calls can share a name.
        int number = longByShort.size() + 1;
        String shortUrl = "tiny/" + number;
        longByShort.put(shortUrl, longUrl);
        return shortUrl;
    }

    public String decode(String shortUrl) {
        return longByShort.get(shortUrl);
    }
}
