#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class RoundRobinLoadBalancer {
public:
    RoundRobinLoadBalancer(vector<string>& servers) : servers(servers), pos(0) {}

    string next() {
        string server = servers[pos];
        pos = (pos + 1) % (int)servers.size();  // after the last place comes 0
        return server;
    }

    void add(string server) {
        servers.push_back(server);
    }

    void remove(string server) {
        int i = find(servers.begin(), servers.end(), server) - servers.begin();
        servers.erase(servers.begin() + i);
        // Every server after place i is now one place to the left.
        if (i < pos) pos--;           // the server due next was one of them, so follow it
        pos %= (int)servers.size();   // the last server was due and has gone: back to 0
    }

private:
    vector<string> servers;
    int pos;  // the place of the server whose turn is next
};
