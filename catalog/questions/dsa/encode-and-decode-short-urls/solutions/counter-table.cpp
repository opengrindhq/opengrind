#include <string>
#include <unordered_map>
using namespace std;

class Codec {
    unordered_map<string, string> longByShort;

public:
    string encode(string longUrl) {
        // A new name for every URL, so no two URLs can share one.
        string shortUrl = "tiny/" + to_string(longByShort.size() + 1);
        longByShort[shortUrl] = longUrl;
        return shortUrl;
    }

    string decode(string shortUrl) {
        return longByShort[shortUrl];
    }
};
