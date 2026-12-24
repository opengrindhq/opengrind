#include <string>
#include <unordered_map>
using namespace std;

class Codec {
    unordered_map<string, string> longByShort;

public:
    string encode(string longUrl) {
        // A new number for every call, so no two calls can share a name.
        int number = longByShort.size() + 1;
        string shortUrl = "tiny/" + to_string(number);
        longByShort[shortUrl] = longUrl;
        return shortUrl;
    }

    string decode(string shortUrl) {
        return longByShort[shortUrl];
    }
};
