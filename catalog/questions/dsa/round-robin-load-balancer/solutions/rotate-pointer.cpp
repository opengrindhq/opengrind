#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class RoundRobinLoadBalancer {
public:
    RoundRobinLoadBalancer(vector<string>& servers) : servers_(servers), pos_(0) {}

    string next() {
        string server = servers_[pos_];
        pos_ = (pos_ + 1) % (int)servers_.size();
        return server;
    }

    void add(string server) {
        servers_.push_back(server);
    }

    void remove(string server) {
        int i = find(servers_.begin(), servers_.end(), server) - servers_.begin();
        servers_.erase(servers_.begin() + i);
        if (i < pos_) pos_--;
        pos_ %= (int)servers_.size();
    }

private:
    vector<string> servers_;
    int pos_;
};
