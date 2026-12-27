#include <deque>
#include <string>
#include <unordered_map>
#include <utility>
using namespace std;

class AuthenticationManager {
    int timeToLive;
    // Token id -> expiry time, for tokens still in the store.
    unordered_map<string, int> expiry;
    // (token id, expiry) pairs in the order their expiries were set; the front expires first.
    deque<pair<string, int>> order;

    void remember(const string& tokenId, int currentTime) {
        int expires = currentTime + timeToLive;
        expiry[tokenId] = expires;
        order.push_back({tokenId, expires});
    }

    void purge(int currentTime) {
        while (!order.empty() && order.front().second <= currentTime) {
            string token = order.front().first;
            int ended = order.front().second;
            order.pop_front();
            // A pair left over from an earlier renewal no longer matches the map, so it is skipped.
            auto it = expiry.find(token);
            if (it != expiry.end() && it->second == ended) expiry.erase(it);
        }
    }

public:
    AuthenticationManager(int timeToLive) : timeToLive(timeToLive) {}

    void generate(string tokenId, int currentTime) {
        remember(tokenId, currentTime);
    }

    void renew(string tokenId, int currentTime) {
        purge(currentTime);
        if (expiry.count(tokenId)) remember(tokenId, currentTime);
    }

    int countUnexpiredTokens(int currentTime) {
        purge(currentTime);
        return (int)expiry.size();
    }
};
