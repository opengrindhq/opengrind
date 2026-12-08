class Codec {
    private final Map<String, String> longByShort = new HashMap<>();

    public String encode(String longUrl) {
        // A new name for every URL, so no two URLs can share one.
        String shortUrl = "tiny/" + (longByShort.size() + 1);
        longByShort.put(shortUrl, longUrl);
        return shortUrl;
    }

    public String decode(String shortUrl) {
        return longByShort.get(shortUrl);
    }
}
