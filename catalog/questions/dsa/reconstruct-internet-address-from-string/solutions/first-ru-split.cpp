#include <string>
using namespace std;

class Solution {
public:
    string rebuildAddress(string s) {
        string protocol = s.compare(0, 4, "http") == 0 ? "http" : "ftp";
        string rest = s.substr(protocol.size());
        size_t cut = rest.find("ru", 1);
        string domain = rest.substr(0, cut);
        string context = rest.substr(cut + 2);
        string address = protocol + "://" + domain + ".ru";
        if (!context.empty()) address += "/" + context;
        return address;
    }
};
