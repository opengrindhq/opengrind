#include <string>
#include <unordered_map>
using namespace std;

class Logger {
    unordered_map<string, int> lastPrinted;  // message -> the time it last printed

public:
    Logger() {}

    bool shouldPrintMessage(int timestamp, string message) {
        auto last = lastPrinted.find(message);
        if (last != lastPrinted.end()) {
            int gap = timestamp - last->second;
            if (gap < 10) return false;
        }
        lastPrinted[message] = timestamp;
        return true;
    }
};
