class Solution {
    public String rebuildAddress(String s) {
        String protocol = s.startsWith("http") ? "http" : "ftp";
        String rest = s.substring(protocol.length());
        int cut = rest.indexOf("ru", 1);
        String domain = rest.substring(0, cut);
        String context = rest.substring(cut + 2);
        String address = protocol + "://" + domain + ".ru";
        if (!context.isEmpty()) address += "/" + context;
        return address;
    }
}
