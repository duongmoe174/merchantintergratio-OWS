const paycollect = require("./PaycollectTest.js");
const onepayout = require("./OnePayOut.js");

function main() {
  //onepayout.getAccountInfo();
  paycollect.verifyOWSIPN();
}

main();
