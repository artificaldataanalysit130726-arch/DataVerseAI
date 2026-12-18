const fs=require('fs'),assert=require('assert');
const code=fs.readFileSync('preview.html','utf8').split('<script>')[1].split('</script>')[0];
new Function(code);
const fit=new Function(code.slice(code.indexOf('function analyse'),code.indexOf('function draw'))+';return analyse')();
assert.equal(fit(fs.readFileSync('Assets/Resources/Orders.csv','utf8')).forecast,308);
assert.equal(fit('Month,Orders\nA,0\nB,0\nC,0').forecast,0);
assert.throws(()=>fit('Month,Orders\nA,2\nB,-1\nC,3'));
console.log('Browser script syntax and 3 data checks passed');
