#include <string>
#include <utility>
#include <vector>
using namespace std;

class Logger {
    vector<pair<int, string>> printed;  // every print so far, as (time, message), oldest first

public:
    Logger() {}

    bool shouldPrintMessage(int timestamp, string message) {
        for (int i = 0; i < (int)printed.size(); i++) {
            int gap = timestamp - printed[i].first;
            if (printed[i].second == message && gap < 10) {
                return false;
            }
        }
        printed.push_back({timestamp, message});
        return true;
    }
};
